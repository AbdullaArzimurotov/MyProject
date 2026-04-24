#!/usr/bin/env python3
import yaml
import argparse
from pathlib import Path

TEST_FILE_TEMPLATE = """// AUTO-GENERATED TESTS. DO NOT EDIT MANUALLY.
// Source: {spec_source}
using System;
using NUnit.Framework;
using Lab.Interfaces;

namespace Module.Tests
{{
    [TestFixture]
    public class {module_name}Tests
    {{
        private I{module_name} _sut;

        [SetUp]
        public void SetUp()
        {{
            _sut = new {module_name}();
        }}

        {test_methods}
    }}
}}
"""

TEST_METHOD_TEMPLATE = """
        [Test]
        [Description("{case_desc}")]
        public void Test_{method_name}_{case_name}()
        {{
            // Arrange
            // Precondition: {pre}
            // Expected: {expected}

            // Act
            {act_code}

            // Assert
            {assert_code}
        }}
"""

def format_input(value):
    if value is None:
        return "null"
    if isinstance(value, str):
        return f'"{value}"'
    if isinstance(value, bool):
        return "true" if value else "false"
    return str(value)

def generate_tests(method):
    blocks = []
    for eq in method.get("equivalence_classes", []):
        inputs_str = ", ".join(format_input(i) for i in eq["inputs"])
        method_name = method["name"]
        if method["signature"].startswith("void"):
            act = f"_sut.{method_name}({inputs_str});"
        else:
            act = f"var result = _sut.{method_name}({inputs_str});"
        assert_code = 'Assert.Pass("Placeholder");'
        case_name = eq["case"].replace(" ", "_").replace("(","").replace(")","").replace("'","")
        blocks.append(TEST_METHOD_TEMPLATE.format(
            case_desc=eq["case"],
            method_name=method_name,
            case_name=case_name,
            pre=method["pre"],
            expected=eq["expected"],
            act_code=act,
            assert_code=assert_code,
            post=method["post"]
        ))
    return blocks

def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--config", default="config.yaml")
    args = parser.parse_args()
    with open(args.config, "r", encoding="utf-8") as f:
        config = yaml.safe_load(f)
    with open(config["spec_path"], "r", encoding="utf-8") as f:
        spec = yaml.safe_load(f)
    module_name = spec["module"]
    all_tests = []
    for method in spec["methods"]:
        all_tests.extend(generate_tests(method))
    content = TEST_FILE_TEMPLATE.format(
        spec_source=config.get("spec_path", "N/A"),
        module_name=module_name,
        test_methods="\n".join(all_tests)
    )
    out_dir = Path(config["output_dir"])
    out_dir.mkdir(parents=True, exist_ok=True)
    out_file = out_dir / f"{module_name}Tests.Generated.cs"
    out_file.write_text(content, encoding="utf-8")
    print(f"[OK] Yaratildi: {out_file}")
    print(f"     Metodlar: {len(spec['methods'])}")
    print(f"     Testlar: {sum(len(m.get('equivalence_classes',[])) for m in spec['methods'])}")

if __name__ == "__main__":
    main()
