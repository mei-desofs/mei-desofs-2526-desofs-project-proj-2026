import { Router } from "express";
import { UserController } from "../Controller/UserController";
import { authMiddleware } from "../middlewares/authMiddleware";
import { authorizeRoles } from "../middlewares/authorizeRoles";

const router = Router();

router.post("/register", UserController.register);
router.post("/login", UserController.login);
// MT1-Solution: deny-by-default — rotas novas abaixo exigem JWT
router.use(authMiddleware);
router.get("/:id", UserController.getById);

router.patch("/startQuarantine/:id", UserController.startQuarantine);
router.patch("/endQuarantine/:id", UserController.endQuarantine);

export default router;


/* ex


router.get(
  "/all",
  authMiddleware,
  authorizeRoles("Admin", "PT"),
  userController.getAllIncludingInactive,
);
*/