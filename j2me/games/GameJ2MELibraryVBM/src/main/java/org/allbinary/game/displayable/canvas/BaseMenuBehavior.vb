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

    Public Class BaseMenuBehavior
        Public Shared f_instance As BaseMenuBehavior

        Shared Sub New()
            BaseMenuBehavior.f_instance = New BaseMenuBehavior()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As BaseMenuBehavior
        Return BaseMenuBehavior.f_instance
        End Function
    

        Public Overridable Overloads Sub onDisplayChangeEvent(ByVal allBinaryGameCanvas_ As AllBinaryGameCanvas, ByVal displayChangeEvent_ As DisplayChangeEvent)
        End Sub
    

        Public Overridable Overloads Sub initSpecialPaint(ByVal allBinaryGameCanvas_ As AllBinaryGameCanvas)
        allBinaryGameCanvas_.setNonBotPaintableP(NullPaintable.getInstance())
        End Sub
    

        Public Overridable Overloads Sub initMenu(ByVal allBinaryGameCanvas_ As AllBinaryGameCanvas)
        End Sub
    

        Public Overridable Overloads Sub updateMenu(ByVal allBinaryGameCanvas_ As AllBinaryGameCanvas)
        End Sub
    

        Public Overridable Overloads Sub popupMenu(ByVal allBinaryGameCanvas_ As AllBinaryGameCanvas)
        End Sub
    

        Public Overridable Overloads Sub closeMenu(ByVal allBinaryGameCanvas_ As AllBinaryGameCanvas)
        End Sub
    End Class

End Namespace

