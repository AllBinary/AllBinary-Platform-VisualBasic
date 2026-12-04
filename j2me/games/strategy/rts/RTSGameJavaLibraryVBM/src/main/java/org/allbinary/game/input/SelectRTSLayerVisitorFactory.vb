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

    Public Class SelectRTSLayerVisitorFactory
        Implements SelectRTSLayerVisitorFactoryInterface
        Public Shared f_instance As SelectRTSLayerVisitorFactory

        Shared Sub New()
            SelectRTSLayerVisitorFactory.f_instance = New SelectRTSLayerVisitorFactory()
        End Sub
    

        Public Shared Overloads Function getInstance() As SelectRTSLayerVisitorFactory
        Return SelectRTSLayerVisitorFactory.f_instance
        End Function
    

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Function create(ByVal selectedRTSLayersPlayerGameInput_ As SelectedRTSLayersPlayerGameInput) As Visitor
        Return New SelectRTSLayerVisitor()
        End Function

        Private Function jimpl_SelectRTSLayerVisitorFactoryInterface_create_1(ByVal jp0 As SelectedRTSLayersPlayerGameInput) As Visitor Implements SelectRTSLayerVisitorFactoryInterface.create
            Return Me.create(jp0)
        End Function
    End Class

End Namespace

