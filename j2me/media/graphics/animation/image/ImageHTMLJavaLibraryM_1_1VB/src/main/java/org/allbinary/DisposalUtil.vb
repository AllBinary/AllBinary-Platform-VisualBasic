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

    Public Class DisposalUtil
        Public Shared f_instance As DisposalUtil

        Shared Sub New()
            DisposalUtil.f_instance = New DisposalUtil()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As DisposalUtil
        Return DisposalUtil.f_instance
        End Function
    

        Public Overridable Overloads Sub disposeImage(ByVal image_ As Image)
        End Sub
    

        Public Overridable Overloads Sub disposeResource(ByVal resource_ As Resource)
        If Not (resource_.isDisposed()) Then
            resource_.dispose()
        End If
        End Sub
    End Class

End Namespace

