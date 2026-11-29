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

    Public Class TransformInfoEntityFactory
    

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance(ByVal transformInfoObjectConfigGeneratorFactoryInterface As TransformInfoObjectConfigGeneratorFactoryInterface, ByVal transformInfoObjectConfigAndManipulatorFactoryInterface As TransformInfoObjectConfigAndManipulatorFactoryBase, ByVal transformInfoFactoryInterface As TransformInfoFactoryInterface) As TransformInfoEntity
        Dim logUtil As LogUtil = LogUtil.getInstance()
        Try
            Return New TransformInfoEntity(transformInfoObjectConfigGeneratorFactoryInterface, transformInfoObjectConfigAndManipulatorFactoryInterface, transformInfoFactoryInterface)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim commonStrings As CommonStrings = CommonStrings.getInstance()
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_ENTITYFACTORYERROR) Then
                logUtil.put(commonStrings.f_EXCEPTION, "TransformInfoEntityFactory", commonStrings.f_GET_INSTANCE, e)
            End If
            Return Nothing
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

