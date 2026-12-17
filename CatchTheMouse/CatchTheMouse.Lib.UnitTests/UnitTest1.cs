using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using CatchTheMouse.Lib;

namespace CatchTheMouse.Lib.UnitTests
{
    [TestClass]
    public class UnitTest1
    {

       


        [TestMethod]
        public void GameOver_ReturnsTrueWhenCatCatchesMouse()
        {
            User user = new User();
            Game game = new Game(5, 5, default, user); //5x5 so the possibility that tom cathes jerry is much bigger

            // Row and Column are read-only, so move the cat to mouse
      
            for (int i = 0; i < 1000 && !game.GameOver; i++)
            {
                game.Play(new Position(0, 0));
            }

            Assert.IsTrue(game.GameOver, "The cat should  catch the mouse");
        }




    }
}
