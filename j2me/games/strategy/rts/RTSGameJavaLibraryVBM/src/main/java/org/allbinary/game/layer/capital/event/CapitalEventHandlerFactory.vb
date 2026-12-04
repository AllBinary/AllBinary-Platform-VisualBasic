' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2003 AllBinary 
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

    Public Class CapitalEventHandlerFactory
        Public Shared f_capitalEventHandlerArray As CapitalEventHandler()

        Shared Sub New()
            CapitalEventHandlerFactory.f_capitalEventHandlerArray = New CapitalEventHandler((10) - 1) {}
        If True Then
        Dim index As Integer = CapitalEventHandlerFactory.f_capitalEventHandlerArray.Length - 1
        Do While index >= 0
            CapitalEventHandlerFactory.f_capitalEventHandlerArray(index) = New CapitalEventHandler()
        jcontinue1:
            index -= 1
        Loop
        End If
        jbreak1:
        End Sub

        Public Sub New()
        End Sub
    
    

        Public Shared Overloads Function getInstance(ByVal groupInterface_ As Group) As CapitalEventHandler
        Dim groupId As Integer = CInt(groupInterface_.getGroupId())
        Return CapitalEventHandlerFactory.f_capitalEventHandlerArray(groupId)
        End Function
    

        Public Shared Overloads Sub removeAll()
        If True Then
        Dim index As Integer = CapitalEventHandlerFactory.f_capitalEventHandlerArray.Length - 1
        Do While index >= 0
            CapitalEventHandlerFactory.f_capitalEventHandlerArray(index).removeAllListeners()
        jcontinue2:
            index -= 1
        Loop
        End If
        jbreak2:
        End Sub
    End Class

End Namespace

