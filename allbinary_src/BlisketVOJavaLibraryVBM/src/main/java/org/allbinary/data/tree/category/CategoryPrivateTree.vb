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

    Public Class CategoryPrivateTree
        Public f_logUtil As LogUtil
        Public f_categoryFactoryInterface As CategoryFactoryInterface

        Private Sub jfields_CategoryPrivateTree()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal categoryFactoryInterface As CategoryFactoryInterface)
            Me.jfields_CategoryPrivateTree()
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_CATEGORY) Then
            Dim commonStrings As CommonStrings = CommonStrings.getInstance()
            Me.f_logUtil.putF(commonStrings.f_START, Me, "CategoryPrivateTree(CategoryFactoryInterface categoryFactoryInterface)")
        End If
        Me.f_categoryFactoryInterface = categoryFactoryInterface
        End Sub
    

        Public Overridable Overloads Sub save(ByVal categoryInterface As CategoryInterface)
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
            Me.f_logUtil.putF("Saving Category File: " & JR.str(categoryInterface.getFilePath()), Me, "save()")
        End If
        Dim document As Document = New CategoryComponent(categoryInterface).toXmlDoc()
        Dim cryptFileWriter As CryptFileWriter = New CryptFileWriter(CategoryData.getInstance().f_UNCRYPTED_EXTENSION, CategoryData.getInstance().f_ENCRYPTED_EXTENSION)
        cryptFileWriter.write(categoryInterface.getFilePath(), document)
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
            Me.f_logUtil.putF("end", Me, "save()")
        End If
        End Sub
    

        Public Overridable Overloads Sub delete(ByVal categoryInterface As CategoryInterface)
        If categoryInterface.isLeaf() Then
            Dim categoryFile As AbFile = AbFile.createAbFileFromAbPath(categoryInterface.getFilePath())
            If categoryFile.delete() Then
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                    Me.f_logUtil.putF("Removed: " & JR.str(categoryInterface.getFilePath()), Me, "delete(CategoryInterface)")
                End If
            End If
        Else
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                Me.f_logUtil.putF("Not a leaf unable to remove", Me, "delete(CategoryInterface)")
            End If
        End If
        End Sub
    End Class

End Namespace

