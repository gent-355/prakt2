namespace TestProject1
{
    [TestClass]
    public sealed class Test1
    {
        [TestMethod]
        public void TestMethod1()
        {
            int number = 10;
            string expected = "Цуркан Арсеній";
            string actual = GroupListApp.StudentRepository.GetStudentByNumber(number);
            Assert.AreEqual(expected, actual);
        }
    }
}
