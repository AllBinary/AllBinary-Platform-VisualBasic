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

    Public Class TransformInfoHttpComposite
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_transformInfoInterface As TransformInfoHttpInterface

        Private Sub jfields_TransformInfoHttpComposite()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Sub New(ByVal transformInfoInterface_ As TransformInfoInterface)
            Me.jfields_TransformInfoHttpComposite()
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
            Me.f_logUtil.putF("View Name: " & JR.str(transformInfoInterface_.getName()), Me, Me.f_commonStrings.f_CONSTRUCTOR)
        End If
        Me.f_transformInfoInterface = CType(transformInfoInterface_, TransformInfoHttpInterface)
        End Sub
    

        Public Overridable Overloads Function getTransformInfoInterface() As TransformInfoInterface
        Return Me.f_transformInfoInterface
        End Function
    

        Public Overridable Overloads Function getWeblisketSession() As WeblisketSession
        Return New WeblisketSession(Me.getPropertiesHashMap(), Me.getPageContext())
        End Function
    

        Public Overridable Overloads Function getPageContext() As PageContext
        Return Me.f_transformInfoInterface.getPageContext()
        End Function
    

        Public Overridable Overloads Function getPropertiesHashMap() As HashMap
        Return Me.f_transformInfoInterface.getPropertiesHashMap()
        End Function
    End Class

End Namespace

