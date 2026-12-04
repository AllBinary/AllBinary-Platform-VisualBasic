' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2006 AllBinary 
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

    Public Class SelectAdvancedRTSLayerVisitorFactory
        Implements SelectRTSLayerVisitorFactoryInterface
        Public Shared f_instance As SelectAdvancedRTSLayerVisitorFactory

        Shared Sub New()
            SelectAdvancedRTSLayerVisitorFactory.f_instance = New SelectAdvancedRTSLayerVisitorFactory()
        End Sub
    

        Public Shared Overloads Function getInstance() As SelectAdvancedRTSLayerVisitorFactory
        Return SelectAdvancedRTSLayerVisitorFactory.f_instance
        End Function
    

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Function create(ByVal selectedRTSLayersPlayerGameInput_ As SelectedRTSLayersPlayerGameInput) As Visitor
        Return New SelectAdvancedRTSLayerVisitor(selectedRTSLayersPlayerGameInput_)
        End Function

        Private Function jimpl_SelectRTSLayerVisitorFactoryInterface_create_1(ByVal jp0 As SelectedRTSLayersPlayerGameInput) As Visitor Implements SelectRTSLayerVisitorFactoryInterface.create
            Return Me.create(jp0)
        End Function
    End Class

End Namespace

