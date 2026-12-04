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

    Public Class MotionGestureInput
        Inherits Input
    

        Public Sub New(ByVal id_ As Integer, ByVal name As String)
            MyBase.New(id_, name)
        
        Dim inputFactory_ As InputFactory = InputFactory.getInstance()
        inputFactory_.add(Me.getId(), Me)
        End Sub
    End Class

End Namespace

