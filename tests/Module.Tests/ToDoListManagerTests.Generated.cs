// AUTO-GENERATED TESTS. DO NOT EDIT MANUALLY.
using System;
using NUnit.Framework;
using Lab.Interfaces;
using Module.Core;

namespace Module.Tests
{
    [TestFixture]
    public class ToDoListManagerTests
    {
        private IToDoListManager _sut;

        [SetUp]
        public void SetUp()
        {
            _sut = new ToDoListManager();
        }

        [Test]
        [Description("Valid tavsif")]
        public void Test_AddTask_Valid_tavsif()
        {
            _sut.AddTask("Hisobot yozish");
            Assert.Pass("Vazifa qoshildi");
        }

        [Test]
        [Description("Bosh satr")]
        public void Test_AddTask_Bosh_satr()
        {
            Assert.Throws<ArgumentException>(() => _sut.AddTask(""));
        }

        [Test]
        [Description("Null qiymat")]
        public void Test_AddTask_Null_qiymat()
        {
            Assert.Throws<ArgumentException>(() => _sut.AddTask(null));
        }

        [Test]
        [Description("Mavjud ID")]
        public void Test_RemoveTask_Mavjud_ID()
        {
            _sut.AddTask("Test vazifa");
            _sut.RemoveTask(1);
            Assert.That(_sut.GetTasks().Length, Is.EqualTo(0));
        }

        [Test]
        [Description("Mavjud bolmagan ID")]
        public void Test_RemoveTask_Mavjud_bolmagan_ID()
        {
            _sut.AddTask("Test vazifa");
            _sut.RemoveTask(999);
            Assert.That(_sut.GetTasks().Length, Is.EqualTo(1));
        }

        [Test]
        [Description("Bajarilmagan vazifa")]
        public void Test_MarkTaskAsCompleted_Bajarilmagan()
        {
            _sut.AddTask("Test");
            _sut.MarkTaskAsCompleted(1);
            Assert.That(_sut.GetTasks()[0], Does.Contain("Выполнена"));
        }

        [Test]
        [Description("Bosh royxat")]
        public void Test_GetTasks_Bosh_royxat()
        {
            Assert.That(_sut.GetTasks().Length, Is.EqualTo(0));
        }

        [Test]
        [Description("Vazifalar bor royxat")]
        public void Test_GetTasks_Vazifalar_bor()
        {
            _sut.AddTask("Vazifa 1");
            Assert.That(_sut.GetTasks().Length, Is.EqualTo(1));
        }
    }
}
