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

    Public Class TransformInfoObjectConfigGeneratorFactory
        Implements TransformInfoObjectConfigGeneratorFactoryInterface
        Public f_logUtil As LogUtil
        Public Shared f_instance As TransformInfoObjectConfigGeneratorFactory

        Shared Sub New()
            TransformInfoObjectConfigGeneratorFactory.f_instance = New TransformInfoObjectConfigGeneratorFactory()
        End Sub

        Private Sub jfields_TransformInfoObjectConfigGeneratorFactory()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As TransformInfoObjectConfigGeneratorFactory
        Return TransformInfoObjectConfigGeneratorFactory.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_TransformInfoObjectConfigGeneratorFactory()
        End Sub
    

        Public Overridable Overloads Function getInstance(ByVal transformInfoInterface_ As TransformInfoInterface) As TransformInfoObjectConfigGenerator
        Dim type As String = CType(transformInfoInterface_.getObjectConfigInterface().getOutputTypeName(), String)
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            Me.f_logUtil.putF("Generating Instance for type: " & JR.str(type), Me, commonStrings_.f_GET_INSTANCE)
        End If
        If ((type Is Nothing) OrElse (JString.compareTo(type, InputOutputTypeData.getInstance().f_RESPONSE) = 0)) OrElse transformInfoInterface_.isChild() Then
            Return New BasicGenerator()
        ElseIf JString.compareTo(type, InputOutputTypeData.getInstance().f_FILE) = 0 Then
            Return New StoreFileGenerator(transformInfoInterface_)
        Else
            Throw JR.toThrow(New JException("No Such TransformInfoObjectConfigGenerator Type"))
        End If
        End Function

        Private Function jimpl_TransformInfoObjectConfigGeneratorFactoryInterface_getInstance_1(ByVal jp0 As TransformInfoInterface) As TransformInfoObjectConfigGenerator Implements TransformInfoObjectConfigGeneratorFactoryInterface.getInstance
            Return Me.getInstance(jp0)
        End Function
    End Class

End Namespace

