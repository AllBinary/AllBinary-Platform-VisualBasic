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

    Public Class AdvancedRTSLayerFormFactory
        Inherits RTSLayerFormFactory
        Public f_logUtil As LogUtil
        Public f_scrollSelectionForm As ScrollSelectionForm

        Private Sub jfields_AdvancedRTSLayerFormFactory()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal label As String, ByVal itemArrayFactoryInterface As ItemArraySingletonFactoryInterface)
            Me.jfields_AdvancedRTSLayerFormFactory()
        Dim scrollSelectionForm_ As ScrollSelectionForm = ScrollSelectionForm.getNullScrollSelectionForm()
        Try
            Dim items As ABCustomItem() = itemArrayFactoryInterface.getItems()
            scrollSelectionForm_ = RTSScrollSelectionFormFactory.getInstance(label, items)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            Me.f_logUtil.put(commonStrings_.f_EXCEPTION, Me, commonStrings_.f_CONSTRUCTOR, e)
            Else
                Throw
            End If
        End Try
        Me.f_scrollSelectionForm = scrollSelectionForm_
        End Sub
    

        Public Overloads Overrides Function getInstance(ByVal rtsLayer_ As RTSLayer) As ScrollSelectionForm
        Return Me.f_scrollSelectionForm
        End Function
    End Class

End Namespace

