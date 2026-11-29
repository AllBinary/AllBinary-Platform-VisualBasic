' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2002 AllBinary 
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

    Public Class LayerCaptionResources
        Public f_RESOURCE As String
        Public Shared f_instance As LayerCaptionResources

        Shared Sub New()
            LayerCaptionResources.f_instance = New LayerCaptionResources()
        End Sub

        Private Sub jfields_LayerCaptionResources()
            Me.f_RESOURCE = "/unit_message_bubbled_box.png"
        End Sub
    

        Public Shared Overloads Function getInstance() As LayerCaptionResources
        Return LayerCaptionResources.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_LayerCaptionResources()
        End Sub
    End Class

End Namespace

