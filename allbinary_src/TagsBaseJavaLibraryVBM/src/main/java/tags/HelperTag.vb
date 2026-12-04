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

    Public Class HelperTag
        Inherits PropertiesTag
        Public f_logUtil As LogUtil
        Public f_tagHelperFactoryInterface As TagHelperFactoryInterface
        Public f_anyType As Object

        Private Sub jfields_HelperTag()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal tagHelperFactoryInterface_ As TagHelperFactoryInterface)
            Me.jfields_HelperTag()
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_JSPTAG) Then
            Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_commonStrings.f_CONSTRUCTOR)
        End If
        Me.f_tagHelperFactoryInterface = tagHelperFactoryInterface_
        End Sub
    

        Public Overridable Overloads Sub setHelper()
        If Me.f_anyType Is Nothing Then
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_JSPTAG) Then
                Me.f_logUtil.putF(JR.str(("Creating TagHelper with: " & ChrW(10) & "")) & JR.str(JR.toString(Me.getPropertiesHashMap())), Me, "doStartTag")
            End If
            Me.f_anyType = Me.f_tagHelperFactoryInterface.getInstance(Me.getPropertiesHashMap(), Me.f_pageContext)
        End If
        End Sub
    

        Public Overridable Overloads Function getHelper() As Object
        Return Me.f_anyType
        End Function
    

        Public Overloads Overrides Function doEndTag() As Integer
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_JSPTAG) Then
            Me.f_logUtil.putF("Tag Ended", Me, "doEndTag")
        End If
        Me.f_anyType = Nothing
        Return MyBase.doEndTag()
        End Function
    End Class

End Namespace

