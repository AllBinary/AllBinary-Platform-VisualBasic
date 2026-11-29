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

    Public Class GenericViewTag
        Inherits TransformTag
        Public f_logUtil As LogUtil
        Public f_output As String
        Public f_file As String

        Private Sub jfields_GenericViewTag()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_GenericViewTag()
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_JSPTAG) Then
            Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_commonStrings.f_CONSTRUCTOR)
        End If
        End Sub
    

        Public Overridable Overloads Sub setOutput(ByVal value As String)
        Me.f_output = value
        Me.getPropertiesHashMap().put(InputOutputTypeData.getInstance().f_NAME, Me.f_output)
        End Sub
    

        Public Overridable Overloads Sub setFile(ByVal value As String)
        Me.f_file = value
        Me.getPropertiesHashMap().put(InputOutputTypeData.getInstance().f_FILE, Me.f_file)
        End Sub
    End Class

End Namespace

