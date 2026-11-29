' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2025 AllBinary 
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

    Public Class NullServiceReferenceFactory
        Public f_NULL_SERVICE_REFERENCE As NullServiceReference
        Public Shared f_instance As NullServiceReferenceFactory

        Shared Sub New()
            NullServiceReferenceFactory.f_instance = New NullServiceReferenceFactory()
        End Sub

        Public Sub New()
            Me.jfields_NullServiceReferenceFactory()
        End Sub

        Private Sub jfields_NullServiceReferenceFactory()
            Me.f_NULL_SERVICE_REFERENCE = New NullServiceReference()
        End Sub
    

        Public Shared Overloads Function getInstance() As NullServiceReferenceFactory
        Return NullServiceReferenceFactory.f_instance
        End Function
    End Class

End Namespace

