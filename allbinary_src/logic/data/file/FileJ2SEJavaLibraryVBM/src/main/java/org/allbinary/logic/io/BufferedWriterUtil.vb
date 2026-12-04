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

    Public Class BufferedWriterUtil
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_commonLabels As CommonLabels
        Public f_REMOVING_OLD As String
        Public Shared f_instance As BufferedWriterUtil

        Shared Sub New()
            BufferedWriterUtil.f_instance = New BufferedWriterUtil()
        End Sub

        Public Sub New()
            Me.jfields_BufferedWriterUtil()
        End Sub

        Private Sub jfields_BufferedWriterUtil()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_commonLabels = CommonLabels.getInstance()
            Me.f_REMOVING_OLD = "Remove old for overwriting: "
        End Sub
    

        Public Shared Overloads Function getInstance() As BufferedWriterUtil
        Return BufferedWriterUtil.f_instance
        End Function
    

        Public Overridable Overloads Sub overwrite(ByVal path As String, ByVal data As String)
        Dim abFile_ As AbFile = AbFile.createAbFile(path)
        If abFile_.exists() Then
            Me.f_logUtil.putF(JR.str(Me.f_REMOVING_OLD) & JR.str(path), Me, Me.f_commonStrings.f_CREATE)
            abFile_.delete()
        Else
            Dim name As String = AbPathData.getInstance().removeNameFromPath(path)
            Dim abFileDirectory As AbFile = AbFile.createAbFile(name)
            If abFileDirectory.exists() Then
            Else
                Dim stringBuilder As StringMaker = New StringMaker()
                Me.f_logUtil.putF(JR.toString(stringBuilder.append(Me.f_commonStrings.f_CREATE).append(Me.f_commonLabels.f_COLON_SEP).append(name)), Me, Me.f_commonStrings.f_CREATE)
                Dim result As Boolean = abFileDirectory.mkdirs()
                stringBuilder.delete(0, stringBuilder.length())
                Me.f_logUtil.putF(JR.toString(stringBuilder.append(Me.f_commonLabels.f_RESULT_).appendboolean(result)), Me, Me.f_commonStrings.f_CREATE)
            End If
        End If
        Me.write(abFile_, data)
        End Sub
    

        Public Overridable Overloads Sub overwrite(ByVal abFile_ As AbFile, ByVal data As String)
        If abFile_.exists() Then
            Me.f_logUtil.putF(JR.str(Me.f_REMOVING_OLD) & JR.str(abFile_.getPath()), Me, Me.f_commonStrings.f_CREATE)
            abFile_.delete()
        Else
            Dim name As String = AbPathData.getInstance().removeNameFromPath(abFile_.getAbsolutePath())
            Dim abFileDirectory As AbFile = AbFile.createAbFile(name)
            If abFileDirectory.exists() Then
            Else
                Dim stringBuilder As StringMaker = New StringMaker()
                Me.f_logUtil.putF(JR.toString(stringBuilder.append(Me.f_commonStrings.f_CREATE).append(Me.f_commonLabels.f_COLON_SEP).append(name)), Me, Me.f_commonStrings.f_CREATE)
                Dim result As Boolean = abFileDirectory.mkdirs()
                stringBuilder.delete(0, stringBuilder.length())
                Me.f_logUtil.putF(JR.toString(stringBuilder.append(Me.f_commonLabels.f_RESULT_).appendboolean(result)), Me, Me.f_commonStrings.f_CREATE)
            End If
        End If
        Me.write(abFile_, data)
        End Sub
    

        Public Overridable Overloads Sub write(ByVal abFile_ As AbFile, ByVal data As String)
        Dim fileOut As BufferedWriter = New BufferedWriter(New FileWriter(AbFileNativeUtil.[get](abFile_)))
        fileOut.write(data, 0, JString.length(data))
        fileOut.newLine()
        fileOut.flush()
        End Sub
    End Class

End Namespace

