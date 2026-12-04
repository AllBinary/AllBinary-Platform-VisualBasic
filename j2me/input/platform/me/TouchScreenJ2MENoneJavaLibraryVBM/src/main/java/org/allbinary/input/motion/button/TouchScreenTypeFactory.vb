' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

'
' AllBinary Open License Version 1
' Copyright (c) 2011 AllBinary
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

    Public Class TouchScreenTypeFactory
        Public Shared f_instance As TouchScreenTypeFactory

        Shared Sub New()
            TouchScreenTypeFactory.f_instance = New TouchScreenTypeFactory()
        End Sub
    

        Public Shared Overloads Function getInstance() As TouchScreenTypeFactory
        Return TouchScreenTypeFactory.f_instance
        End Function
    

        Public Sub New()
        Dim touchScreenFactory_ As TouchScreenFactory = TouchScreenFactory.getInstance()
        touchScreenFactory_.setTouch(False)
        End Sub
    End Class

End Namespace

