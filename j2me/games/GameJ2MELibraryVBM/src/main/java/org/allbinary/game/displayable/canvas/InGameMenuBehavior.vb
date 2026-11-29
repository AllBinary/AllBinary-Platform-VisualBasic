' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2022 AllBinary 
'  
' By agreeing to this license you and any business entity you represent are 
' legally bound to the AllBinary Open License Version 1 legal agreement. 
'  
' You may obtain the AllBinary Open License Version 1 legal agreement from 
' AllBinary or the root directory of AllBinary's AllBinary Platform repository. 
'  
' Created By: Travis Berthelot 
'   
Namespace AllBinary

    Public Class InGameMenuBehavior
        Inherits BaseMenuBehavior
        Public Shared f_instanceC As InGameMenuBehavior

        Shared Sub New()
            InGameMenuBehavior.f_instanceC = New InGameMenuBehavior()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As InGameMenuBehavior
        Return InGameMenuBehavior.f_instanceC
        End Function
    

        Public Overloads Overrides Sub onDisplayChangeEvent(ByVal allBinaryGameCanvas As AllBinaryGameCanvas, ByVal displayChangeEvent As DisplayChangeEvent)
        allBinaryGameCanvas.updateMenuFromEvent(displayChangeEvent)
        End Sub
    

        Public Overloads Overrides Sub initSpecialPaint(ByVal allBinaryGameCanvas As AllBinaryGameCanvas)
        allBinaryGameCanvas.setNonBotPaintableP(New GameCanvasNonBotPaintable(allBinaryGameCanvas))
        End Sub
    

        Public Overloads Overrides Sub initMenu(ByVal allBinaryGameCanvas As AllBinaryGameCanvas)
        allBinaryGameCanvas.initMenu2()
        End Sub
    

        Public Overloads Overrides Sub updateMenu(ByVal allBinaryGameCanvas As AllBinaryGameCanvas)
        allBinaryGameCanvas.initMenu2()
        End Sub
    

        Public Overloads Overrides Sub popupMenu(ByVal allBinaryGameCanvas As AllBinaryGameCanvas)
        allBinaryGameCanvas.popupMenu2()
        End Sub
    

        Public Overloads Overrides Sub closeMenu(ByVal allBinaryGameCanvas As AllBinaryGameCanvas)
        allBinaryGameCanvas.closeMenu2()
        End Sub
    End Class

End Namespace

