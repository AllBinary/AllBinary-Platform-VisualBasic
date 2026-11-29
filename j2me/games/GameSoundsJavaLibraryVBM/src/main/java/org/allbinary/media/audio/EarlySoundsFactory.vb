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

    Public Class EarlySoundsFactory
        Inherits BaseSoundsFactory
        Public Shared f_instance As EarlySoundsFactory

        Shared Sub New()
            EarlySoundsFactory.f_instance = New EarlySoundsFactory()
        End Sub

        Public Sub New()
        End Sub
    

        Public Overloads Overrides Function getSoundInterfaceArray() As Sound()
        Dim soundInterfaceArray As Sound() = New Sound((2) - 1) {}
        Dim index As Integer = 0
        soundInterfaceArray(JR.postInc(index)) = SelectSound.getInstance()
        soundInterfaceArray(JR.postInc(index)) = ErrorSound.getInstance()
        Return soundInterfaceArray
        End Function
    

        Public Shared Overloads Function getInstance() As EarlySoundsFactory
        Return EarlySoundsFactory.f_instance
        End Function
    End Class

End Namespace

